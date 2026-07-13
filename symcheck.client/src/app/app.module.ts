import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppComponent } from './app.component';
import { IonicModule } from '@ionic/angular';
import { NavbarComponent } from './features/navbar/navbar.component';
import { LoginComponent } from './features/login/login.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AppRoutingModule } from './app-routing.module';
import { StartComponent } from './features/start/start.component';
import { HomeComponent } from './features/home/home.component';
import { RegisterComponent } from './features/register/register.component';
import { DisplayComponent } from './features/display/display.component';
import { HistoryComponent } from './features/history/history.component';
import { NgChartsModule } from 'ng2-charts';
import { ProfileComponent } from './features/profile/profile.component';
import { ConsultationComponent } from './features/consultation/consultation.component';
import { PredictComponent } from './features/predict/predict.component';
import { DiseaseInfoComponent } from './features/disease-info/disease-info.component';

@NgModule({
  declarations: [
    AppComponent,
    NavbarComponent,
    LoginComponent,
    StartComponent,
    HomeComponent,
    RegisterComponent,
    DisplayComponent,
    HistoryComponent,
    ProfileComponent,
    ConsultationComponent,
    PredictComponent,
    DiseaseInfoComponent,
  ],
  imports: [
    BrowserModule, HttpClientModule,
    IonicModule.forRoot(),
    ReactiveFormsModule,
    AppRoutingModule,
    IonicModule,  
    FormsModule,
    NgChartsModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
