import { Routes } from '@angular/router';
import { MainPage } from './main-page/main-page';
import { Signin } from './auth/signin/signin';
import { Signup } from './auth/signup/signup';
import { ServerChat } from './server-chat/server-chat';
import { authGuard } from '../core/services/auth-guard';

export const routes: Routes = [
    {
        path: 'auth/signin',
        component: Signin,
    },
    {
        path: 'auth/signup',
        component: Signup,
    },
    {
        path: '',
        component: MainPage,
        canActivate: [authGuard],
    },
    {
        path: 'servers/:id',
        component: MainPage,
        canActivate: [authGuard],
        children: [
            {
                path: 'channels/:channelId',
                component: ServerChat,
            },
        ],
    },
    {
        path: "**", redirectTo: ''
    }
];
