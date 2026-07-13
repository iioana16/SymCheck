import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { LoginComponent } from './features/login/login.component';
import { RegisterComponent } from './features/register/register.component';
import { StartComponent } from './features/start/start.component';
import { HomeComponent } from './features/home/home.component';
import { AuthGuard } from './guards/auth.guard';
import { DisplayComponent } from './features/display/display.component';
import { HistoryComponent } from './features/history/history.component';
import { ProfileComponent } from './features/profile/profile.component';
import { ConsultationComponent } from './features/consultation/consultation.component';
import { PredictComponent } from './features/predict/predict.component';
import { DiseaseInfoComponent } from './features/disease-info/disease-info.component';

const routes: Routes = [
  { path: '', component: StartComponent },      
  { path: 'login', component: LoginComponent }, 
  { path: 'register', component: RegisterComponent },
  { path: 'home', component: HomeComponent, canActivate: [AuthGuard] },
  { path: 'predict', component: PredictComponent, canActivate: [AuthGuard] },
  { path: 'display', component: DisplayComponent, canActivate: [AuthGuard] },
  { path: 'history', component: HistoryComponent, canActivate: [AuthGuard] },
  { path: 'profile', component: ProfileComponent, canActivate: [AuthGuard] },
  { path: 'consultation', component: ConsultationComponent, canActivate: [AuthGuard] },
  { path: 'disease-info', component: DiseaseInfoComponent, canActivate: [AuthGuard] },
  { path: '**', redirectTo: '' }                
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
