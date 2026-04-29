import { Routes } from '@angular/router';
import { authGuard } from '../core/services/auth-guard';

export const routes: Routes = [
    {
        path: 'auth/signin',
        loadComponent: () => import('./auth/signin/signin').then((m) => m.Signin),
    },
    {
        path: 'auth/signup',
        loadComponent: () => import('./auth/signup/signup').then((m) => m.Signup),
    },
    {
        path: '',
        loadComponent: () => import('./main-page/main-page').then((m) => m.MainPage),
        canActivate: [authGuard],
    },
    {
        path: 'servers/:id',
        loadComponent: () => import('./main-page/main-page').then((m) => m.MainPage),
        canActivate: [authGuard],
        children: [
            {
                path: 'channels/:channelId',
                loadComponent: () => import('./server-chat/server-chat').then((m) => m.ServerChat),
            },
        ],
    },
    {
        path: "**", redirectTo: ''
    }
];
