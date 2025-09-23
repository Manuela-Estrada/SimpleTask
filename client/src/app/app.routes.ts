import { Routes } from '@angular/router';
import { RegisterComponent } from './features/auth/register/register.component';
import { MainLayoutComponent } from './shared/layouts/main-layout/main-layout.component';
import { LoginComponent } from './features/auth/login/login.component';

export const routes: Routes = [
    { path: 'register', component: RegisterComponent },
    { path: 'mainLayout', component: MainLayoutComponent },
    { path: 'login', component: LoginComponent },
    { path: '**', redirectTo: 'register', pathMatch: 'full' }
];
