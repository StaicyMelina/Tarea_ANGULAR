import { NgModule } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { TARJETACREDITO } from "./COMPONENTS/tarjeta-credito/tarjeta-credito";
import { Component, signal } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { BrowserModule } from "@angular/platform-browser";

import { ToastrService } from 'ngx-toastr';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    TARJETACREDITO,
    ReactiveFormsModule,
    HttpClientModule 
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App {
  protected readonly title = signal('TARJETA_CREDITO_FE');
  
}

