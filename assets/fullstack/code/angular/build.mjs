import fs from 'node:fs';
import {spawnSync} from 'node:child_process';
import * as esbuild from 'esbuild';
fs.mkdirSync('dist',{recursive:true});
const compiler=spawnSync(process.execPath,['node_modules/@angular/compiler-cli/bundles/src/bin/ngc.js','-p','tsconfig.json'],{encoding:'utf8'});
if(compiler.status!==0){process.stdout.write(compiler.stdout||'');process.stderr.write(compiler.stderr||String(compiler.error||''));process.exit(compiler.status??1);}
await esbuild.build({entryPoints:['compiled/browser-tests.js'],bundle:true,format:'esm',platform:'browser',outfile:'dist/tests.js'});
await esbuild.build({entryPoints:['compiled/hydrate.js'],bundle:true,format:'esm',platform:'browser',outfile:'dist/hydrate.js'});
await esbuild.build({entryPoints:['compiled/ssr.js'],bundle:true,format:'esm',platform:'node',packages:'external',outfile:'dist/ssr.mjs'});
fs.writeFileSync('dist/index.html','<!doctype html><html><head><meta charset="utf-8"></head><body><h1>Angular19 behavior tests</h1><script type="module" src="tests.js"></script></body></html>');
const {render}=await import('./dist/ssr.mjs');let html=await render();
html=html.replace('</body>','<script>window.KH_SERVER_BUTTON=document.getElementById("hydrate-counter");</script><script type="module" src="hydrate.js"></script></body>');
fs.writeFileSync('dist/hydration.html',html);console.log('Angular AOT and server render complete.');
