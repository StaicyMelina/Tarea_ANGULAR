import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { TARJETA } from '../../SERVICES/tarjeta';
import { error } from 'console';

@Component({
  selector: 'app-tarjeta-credito',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './tarjeta-credito.html',
  styleUrl: './tarjeta-credito.css',
})
export class TARJETACREDITO implements OnInit {
  ListTarjetas: any[] = [];
  
  accion = 'Agregar';
  id: number | undefined;

  form: FormGroup;

  constructor(private fb: FormBuilder, 
              private toastr: ToastrService,
              private _TARJETA: TARJETA) {
    this.form = this.fb.group({ 
      TITULAR: ['', Validators.required], 
      NUMERO_TARJETA: ['', [Validators.required, Validators.maxLength(16), Validators.minLength(16)]], 
      FECHA_EXPIRACION: ['', [Validators.required, Validators.maxLength(5), Validators.minLength(5)]], 
      CVV: ['', [Validators.required, Validators.maxLength(3), Validators.minLength(3)]]
    });
  };

  ngOnInit(): void{
    this.ObtenerTarjetas();
  }

  ObtenerTarjetas(){
    this._TARJETA.getListTarjetas().subscribe(data => {
      console.log(data);
      this.ListTarjetas = data;
    }, error => {
      console.log(error);
    });
  }

  GuardarTarjeta (){

    const tarjeta: any = {    
      TITULAR: this.form.get('TITULAR')?.value,    
      NUMERO_TARJETA: this.form.get('NUMERO_TARJETA')?.value, 
      FECHA_EXPIRACION: this.form.get('FECHA_EXPIRACION')?.value,
      CVV: this.form.get('CVV')?.value,
    };

    if (this.id == undefined) {
      //Se agregara una nueva tarjeta
      this._TARJETA.SaveTarjeta(tarjeta).subscribe(data => {

      this.toastr.success('La tarjeta fue registrada con éxito', 'Tarjeta Registrada');
      this.ObtenerTarjetas();
      this.form.reset();
    }, error => {
      this.toastr.error('Lo siento ha ocurrido un error', 'Error');
      console.log(error);
    });

    }else{
      //Se editara una tarjeta existente
      tarjeta.id = this.id;

      this._TARJETA.UpdateTarjeta(this.id, tarjeta).subscribe(data =>{
        this.form.reset();
        this.accion = 'Agregar';
        this.id = undefined;
        this.toastr.info('La tarjeta fue actualizada con éxito', 'Tarjeta Actualizada');
        this.ObtenerTarjetas();
        }, error => {
          console.log(error);
        });
    }

  }

  EliminarTarjeta(id: number){

    this._TARJETA.DeleteTarjeta(id).subscribe(data => {
      this.toastr.error('La tarjeta fue eliminada con éxito', 'Tarjeta Eliminada');
      this.ObtenerTarjetas();
    }, error => {
      console.log(error);
    })
  }

  EditarTarjeta(tarjeta: any){
    this.accion = 'Editar';
    this.id = tarjeta.id;

    this.form.patchValue ({

      TITULAR: tarjeta.titular,
      NUMERO_TARJETA: tarjeta.numerO_TARJETA,
      FECHA_EXPIRACION: tarjeta.fechA_EXPIRACION, 
      CVV: tarjeta.cvv
    })

  }

}
