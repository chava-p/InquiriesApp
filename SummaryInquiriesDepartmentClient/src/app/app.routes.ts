import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: 'inquiries-form',
        loadComponent: () => import('../components/inquiries-form/inquiries-form.component').then((m) => m.InquiriesFormComponent)
    },
    {
        path: 'reports',
        loadComponent: () => import('../components/reports/reports.component').then((m) => m.ReportsComponent)
    }
];
