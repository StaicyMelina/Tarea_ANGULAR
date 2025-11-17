import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { get } from 'http';
import { Observable } from 'rxjs';
import { observableToBeFn } from 'rxjs/internal/testing/TestScheduler';

@Injectable({
  providedIn: 'root',
})
export class TARJETA {
  private MyAppUrl = 'https://localhost:44371/';
  private MyApiUrl = 'api/TARJETA/'

  constructor(private http: HttpClient) {}

    getListTarjetas(): Observable<any> {

      return this.http.get(this.MyAppUrl + this.MyApiUrl);
    }

    DeleteTarjeta(id: number): Observable<any> {
      return this.http.delete(this.MyAppUrl + this.MyApiUrl + id)
    }

    SaveTarjeta(tarjeta: any): Observable<any> {
      return this.http.post(this.MyAppUrl + this.MyApiUrl, tarjeta)
    }

    UpdateTarjeta(id: number, tarjeta: any): Observable<any> {
      return this.http.put(this.MyAppUrl + this.MyApiUrl + id, tarjeta);
    }

}

