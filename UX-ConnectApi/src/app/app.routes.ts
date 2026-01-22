import { Routes } from '@angular/router';
import { LoginComponent } from './component/login/login.component';
import { NavbarComponent } from './component/navbar/navbar.component';
import { DashboardComponent } from './component/dashboard/dashboard.component';
import { routgurdGuard } from './routguard/routgurd.guard';
import { ProductComponent } from './component/component/product/product.component';

export const routes: Routes = [
    { path: "login", component: LoginComponent },
    { path: "navbar", component: NavbarComponent },
    { path: "dashboard", component: DashboardComponent, canActivate: [routgurdGuard], data: { roles: ['Admin'] } },
    { path: "products", component: ProductComponent },

];
