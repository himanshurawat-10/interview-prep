import 'zone.js/node';
import '@angular/compiler';
import {bootstrapApplication,provideClientHydration} from '@angular/platform-browser';
import {provideServerRendering,renderApplication} from '@angular/platform-server';
import {HydrationCase} from './cases';

export async function render(){
 return renderApplication(context=>bootstrapApplication(HydrationCase,{providers:[provideServerRendering(),provideClientHydration()]},context),{
  document:'<!doctype html><html><head><meta charset="utf-8"><title>Hydration fixture</title></head><body><kh-hydration></kh-hydration></body></html>',url:'http://localhost/'
 });
}
