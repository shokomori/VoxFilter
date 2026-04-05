import { Routes } from '@angular/router';
import { Processing } from './pages/processing/processing';
import { Result } from './pages/result/result';
import { Upload } from './pages/upload/upload';

export const routes: Routes = [
	{ path: '', pathMatch: 'full', redirectTo: 'upload' },
	{ path: 'upload', component: Upload },
	{ path: 'processing', component: Processing },
	{ path: 'result', component: Result },
	{ path: '**', redirectTo: 'upload' },
];
