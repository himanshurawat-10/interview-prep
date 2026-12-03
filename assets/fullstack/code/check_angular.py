"""Serve the built Angular fixtures and verify them in installed Chrome.
Install Python playwright first. This needs Node 22 and npm ci/build in angular/.
"""
import asyncio,functools,http.server,json,os,threading
from pathlib import Path
from playwright.async_api import async_playwright
ROOT=Path(__file__).resolve().parent


async def main():
    class Quiet(http.server.SimpleHTTPRequestHandler):
        def log_message(self,*args):pass
    server=http.server.ThreadingHTTPServer(('127.0.0.1',0),functools.partial(Quiet,directory=str(ROOT/'angular/dist')))
    threading.Thread(target=server.serve_forever,daemon=True).start()
    try:
        async with async_playwright() as p:
            # CHROME_PATH can select another installed Chrome binary.
            options={'headless':True}
            if os.environ.get('CHROME_PATH'):options['executable_path']=os.environ['CHROME_PATH']
            else:options['channel']='chrome'
            browser=await p.chromium.launch(**options);page=await browser.new_page();errors=[]
            page.on('pageerror',lambda e:errors.append(str(e)))
            base=f'http://127.0.0.1:{server.server_port}/'
            await page.goto(base);await page.wait_for_function('window.KH_RESULTS || window.KH_ERROR',timeout=30000)
            assert not await page.evaluate('window.KH_ERROR')
            actual=await page.evaluate('window.KH_RESULTS')
            await page.goto(base+'hydration.html');await page.wait_for_function('window.KH_HYDRATED || window.KH_HYDRATION_ERROR',timeout=30000)
            assert not await page.evaluate('window.KH_HYDRATION_ERROR')
            assert await page.evaluate('window.KH_REUSED')
            await page.locator('#hydrate-counter').click();await page.wait_for_function('document.getElementById("hydrate-counter").textContent.includes("Count 1")')
            actual['angular-hydration']={'server_rendered':True,'node_reused':True,'click_count':1,'browser_global_guard':True}
            assert actual==json.loads((ROOT/'expected_angular.json').read_text()),actual
            assert not errors,errors
            await browser.close();print('6 Angular browser/SSR cases passed.')
    finally:server.shutdown();server.server_close()


if __name__=='__main__':asyncio.run(main())
