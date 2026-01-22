import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { AuthService } from './app/services/Auth/auth.service';
import { routes } from './app/app.routes';
import { provideRouter } from '@angular/router';
import { authInterceptor } from './app/auth.interceptor';

bootstrapApplication(AppComponent,appConfig)
  .catch((err) => console.error(err));
