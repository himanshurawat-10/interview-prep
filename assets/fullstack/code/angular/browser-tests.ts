import 'zone.js';
import 'zone.js/testing';
import '@angular/compiler';
import {TestBed} from '@angular/core/testing';
import {BrowserDynamicTestingModule,platformBrowserDynamicTesting} from '@angular/platform-browser-dynamic/testing';
import {HttpTestingController,provideHttpClientTesting} from '@angular/common/http/testing';
import {provideHttpClient} from '@angular/common/http';
import {provideRouter,Router} from '@angular/router';
import {RouterTestingHarness} from '@angular/router/testing';
import {FixtureAuth,FormsCase,IdentityCase,PrivatePage,SafeHtmlCase,SearchCase,fixtureRoutes} from './cases';

declare global {interface Window {KH_RESULTS:Record<string,unknown>;KH_ERROR?:string;__attack?:number;}}
function check(value:unknown,message:string){if(!value)throw new Error(message);}
const results:Record<string,unknown>={};
TestBed.initTestEnvironment(BrowserDynamicTestingModule,platformBrowserDynamicTesting());

async function main(){
 TestBed.configureTestingModule({imports:[SearchCase],providers:[provideHttpClient(),provideHttpClientTesting()]});
 const search=TestBed.createComponent(SearchCase);search.detectChanges();const http=TestBed.inject(HttpTestingController);
 search.componentInstance.terms.next('old');const old=http.expectOne('/search?q=old');
 search.componentInstance.terms.next('new');check(old.cancelled,'old search was not cancelled');
 http.expectOne('/search?q=new').flush([{id:2,name:'new result'}]);search.detectChanges();
 check(search.nativeElement.textContent.includes('new result'),'new result missing');
 search.componentInstance.terms.next('error');http.expectOne('/search?q=error').flush({}, {status:500,statusText:'fixture failure'});
 search.componentInstance.terms.next('recovered');http.expectOne('/search?q=recovered').flush([{id:3,name:'recovered'}]);search.detectChanges();
 check(search.nativeElement.textContent.includes('recovered'),'stream died after error');
 search.componentInstance.terms.next('pending');const pending=http.expectOne('/search?q=pending');search.destroy();check(pending.cancelled,'destroy did not cancel');http.verify();
 results['angular-search']={old_cancelled:true,recovered:true,destroy_cancelled:true};TestBed.resetTestingModule();

 TestBed.configureTestingModule({imports:[IdentityCase]});const identity=TestBed.createComponent(IdentityCase);identity.detectChanges();
 const first=identity.nativeElement.querySelector('[data-row="1"]');check(identity.componentInstance.total()===3,'initial total');
 identity.componentInstance.mutateWrong();check(identity.componentInstance.total()===3,'reference-equal update unexpectedly notified');
 identity.componentInstance.updateCorrect();identity.detectChanges();check(identity.componentInstance.total()===6,'immutable update failed');
 identity.componentInstance.reorder();identity.detectChanges();check(identity.nativeElement.querySelector('[data-row="1"]')===first,'track lost DOM identity');
 results['angular-identity']={same_reference_total:3,immutable_total:6,node_reused:true};identity.destroy();TestBed.resetTestingModule();

 TestBed.configureTestingModule({imports:[FormsCase],providers:[provideHttpClient(),provideHttpClientTesting()]});const form=TestBed.createComponent(FormsCase);form.detectChanges();const validation=TestBed.inject(HttpTestingController);
 check(form.componentInstance.form.hasError('range'),'cross-field range missing');
 form.componentInstance.form.controls.end.setValue('2026-02-03');form.componentInstance.username.setValue('alice');check(form.componentInstance.username.pending,'async validation not pending');
 validation.expectOne('/available?name=alice').flush({taken:true});check(form.componentInstance.username.hasError('taken'),'taken user accepted');
 form.componentInstance.username.setValue('offline');validation.expectOne('/available?name=offline').flush({}, {status:503,statusText:'offline'});check(form.componentInstance.username.hasError('unavailable'),'failure incorrectly became valid');
 form.componentInstance.username.setValue('bob');validation.expectOne('/available?name=bob').flush({taken:false});form.detectChanges();check(form.componentInstance.form.valid,'valid form rejected');
 check(!Object.prototype.hasOwnProperty.call(form.componentInstance.form.value,'internalNote'),'disabled value leaked');check(form.componentInstance.form.getRawValue().internalNote==='server-owned','raw disabled value missing');
 results['angular-forms']={range_rejected:true,pending:true,taken_rejected:true,network_failed_closed:true,recovered:true,disabled_omitted:true,raw_includes_disabled:true};validation.verify();form.destroy();TestBed.resetTestingModule();

 let loads=0;PrivatePage.created=0;TestBed.configureTestingModule({providers:[provideRouter(fixtureRoutes(()=>loads++))]});
 const router=await RouterTestingHarness.create('/private');check(TestBed.inject(Router).url==='/login','guard did not redirect');check(loads===0&&PrivatePage.created===0,'denied route loaded');
 TestBed.inject(FixtureAuth).signedIn.set(true);await router.navigateByUrl('/private');check(loads===1&&PrivatePage.created===1,'allowed route did not load');
 results['angular-router']={denied_loader_calls:0,allowed_loader_calls:loads,private_instances:PrivatePage.created};TestBed.resetTestingModule();

 TestBed.configureTestingModule({imports:[SafeHtmlCase]});const safe=TestBed.createComponent(SafeHtmlCase);safe.detectChanges();
 check(safe.nativeElement.querySelector('strong')?.textContent==='OK','safe markup removed');check(!safe.nativeElement.querySelector('script'),'script survived sanitizer');check(safe.nativeElement.querySelector('img').getAttribute('onerror')===null,'event handler survived');check(window.__attack===undefined,'attack executed');
 results['angular-sanitization']={safe_markup:true,script_removed:true,handler_removed:true,executed:false};safe.destroy();TestBed.resetTestingModule();
 window.KH_RESULTS=results;
}
main().catch(error=>{window.KH_ERROR=String(error?.stack||error);console.error(error);});
