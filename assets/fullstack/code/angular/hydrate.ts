import 'zone.js';
import '@angular/compiler';
import {bootstrapApplication,provideClientHydration} from '@angular/platform-browser';
import {HydrationCase} from './cases';
declare global{interface Window{KH_HYDRATED?:boolean;KH_REUSED?:boolean;KH_HYDRATION_ERROR?:string;KH_SERVER_BUTTON?:Element|null;}}
bootstrapApplication(HydrationCase,{providers:[provideClientHydration()]}).then(async app=>{
 await app.whenStable();window.KH_REUSED=document.getElementById('hydrate-counter')===window.KH_SERVER_BUTTON;window.KH_HYDRATED=true;
}).catch(error=>window.KH_HYDRATION_ERROR=String(error?.stack||error));
