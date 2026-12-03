import {ChangeDetectionStrategy,Component,Injectable,PLATFORM_ID,computed,inject,signal} from '@angular/core';
import {isPlatformBrowser} from '@angular/common';
import {HttpClient} from '@angular/common/http';
import {toSignal} from '@angular/core/rxjs-interop';
import {AbstractControl,FormControl,FormGroup,ReactiveFormsModule,ValidationErrors,Validators} from '@angular/forms';
import {CanMatchFn,Router} from '@angular/router';
import {Subject,catchError,distinctUntilChanged,map,of,switchMap} from 'rxjs';

// BEGIN angular-search
@Component({selector:'kh-search',standalone:true,template:`@for (item of results(); track item.id) {<p>{{item.name}}</p>}`})
export class SearchCase {
 readonly http=inject(HttpClient);
 readonly terms=new Subject<string>();
 readonly results=toSignal(this.terms.pipe(distinctUntilChanged(),switchMap(term=>
   this.http.get<{id:number,name:string}[]>('/search?q='+encodeURIComponent(term))
     .pipe(catchError(()=>of([]))))),{initialValue:[]});
}
// END angular-search
// BEGIN angular-identity
@Component({selector:'kh-identity',standalone:true,changeDetection:ChangeDetectionStrategy.OnPush,
 template:`<p id="total">{{total()}}</p>@for(item of items();track item.id){<input [attr.data-row]="item.id" [value]="item.count">}`})
export class IdentityCase {
 readonly items=signal([{id:1,count:1},{id:2,count:2}]);
 readonly total=computed(()=>this.items().reduce((sum,item)=>sum+item.count,0));
 mutateWrong(){const same=this.items();same[0].count=9;this.items.set(same);}
 updateCorrect(){this.items.update(items=>items.map(item=>item.id===1?{...item,count:4}:item));}
 reorder(){this.items.update(items=>[...items].reverse());}
}
// END angular-identity
// BEGIN angular-forms
@Component({selector:'kh-forms',standalone:true,imports:[ReactiveFormsModule],template:`
 <form [formGroup]="form"><label>User <input formControlName="username"></label>
 <label>Start <input formControlName="start"></label><label>End <input formControlName="end"></label>
 <button [disabled]="form.invalid || form.pending">Save</button></form>`})
export class FormsCase {
 readonly http=inject(HttpClient);
 readonly username=new FormControl('',{nonNullable:true,validators:[Validators.required],asyncValidators:[control=>
   this.http.get<{taken:boolean}>('/available?name='+encodeURIComponent(control.value))
     .pipe(map(r=>r.taken?{taken:true}:null),catchError(()=>of({unavailable:true})))]});
 readonly form=new FormGroup({username:this.username,start:new FormControl('2026-02-02',{nonNullable:true}),
   end:new FormControl('2026-02-01',{nonNullable:true}),internalNote:new FormControl({value:'server-owned',disabled:true},{nonNullable:true})},
   {validators:[(control:AbstractControl):ValidationErrors|null=>control.get('start')!.value>control.get('end')!.value?{range:true}:null]});
}
// END angular-forms
// BEGIN angular-router
@Injectable({providedIn:'root'})
export class FixtureAuth {readonly signedIn=signal(false);}
export const allowSignedIn:CanMatchFn=()=>inject(FixtureAuth).signedIn()?true:inject(Router).parseUrl('/login');
@Component({selector:'kh-login',standalone:true,template:'<p>Login required</p>'})export class LoginPage{}
@Component({selector:'kh-private',standalone:true,template:'<p>Private fixture page</p>'})export class PrivatePage {static created=0;constructor(){PrivatePage.created++;}}
export function fixtureRoutes(loaded:()=>void){return [
 {path:'private',canMatch:[allowSignedIn],loadComponent:async()=>{loaded();return PrivatePage;}},
 {path:'login',component:LoginPage}
];}
// END angular-router
// BEGIN angular-sanitization
@Component({selector:'kh-safe-html',standalone:true,template:`<div id="content" [innerHTML]="untrusted"></div>`})
export class SafeHtmlCase {
 readonly untrusted='<strong>OK</strong><img src="data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///ywAAAAAAQABAAACAUwAOw==" onerror="window.__attack=1"><script>window.__attack=1</script>';
}
// END angular-sanitization
// BEGIN angular-hydration
@Component({selector:'kh-hydration',standalone:true,template:`<button id="hydrate-counter" (click)="increment()">Count {{count()}}</button>`})
export class HydrationCase {
 readonly count=signal(0);
 readonly storageValue=isPlatformBrowser(inject(PLATFORM_ID))?globalThis.localStorage.getItem('fixture'):null;
 increment(){this.count.update(n=>n+1);}
}
// END angular-hydration
