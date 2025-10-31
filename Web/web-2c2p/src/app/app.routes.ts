import { Routes } from '@angular/router';
import { FileUpload } from './pages/file-upload/file-upload';
import { TransactionQuery } from './pages/transaction-query/transaction-query';

export const routes: Routes = [
    {path: '', redirectTo: '/file-upload', pathMatch: 'full'},
    {path: 'file-upload', component: FileUpload},
    {path: 'query-transactions', component: TransactionQuery},
    {path: '**', redirectTo: ''}
];
