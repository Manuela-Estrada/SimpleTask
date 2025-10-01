import { Routes } from '@angular/router';
import { RegisterComponent } from './features/auth/register/register.component';
import { LoginComponent } from './features/auth/login/login.component';
import { StartupDashboardComponent } from './features/dashboard/startup-dashboard/startup-dashboard.component';
import { CreateOrganizationComponent } from './features/organization/create-organization/create-organization.component';
import { AuthGuard } from './core/guards/auth.guard';
import { BoardsComponent } from './features/boards/board-organization/boards.component';
import { BoardPageComponent } from './features/boards/board-page/board-page.component';
import { CreateTaskComponent } from './features/tasks/create-task/create-task.component';
import { TaskDetailComponent } from './features/tasks/task-detail/task-detail.component';
import { HomeComponent } from './features/dashboard/home/home.component';

export const routes: Routes = [
    { path: 'register', component: RegisterComponent },
    { path: 'login', component: LoginComponent },
    {path: 'home', component: HomeComponent, canActivate: [AuthGuard]},
    { path: 'startup-dashboard', component: StartupDashboardComponent, canActivate: [AuthGuard] },
    { path: 'create-organization', component: CreateOrganizationComponent, canActivate: [AuthGuard] },
    { path: 'org/:orgId', component: BoardsComponent, canActivate: [AuthGuard] },
    { path: 'org/:orgId/board/:boardId', component: BoardPageComponent, canActivate: [AuthGuard] },
    { path: 'org/:orgId/board/:boardId/create-task', component: CreateTaskComponent, canActivate: [AuthGuard] },
    { path: 'org/:orgId/board/:boardId/task/:taskId', component: TaskDetailComponent, canActivate: [AuthGuard] },
    { path: '**', redirectTo: 'login', pathMatch: 'full' }
];
