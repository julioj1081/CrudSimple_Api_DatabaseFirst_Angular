//Se agregan ng generate component photo
//Se importa
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PhotoService } from 'src/Services/ApiService';
import { Photo } from 'src/Models/Photo';

@Component({
  selector: 'app-photo',
  templateUrl: './photo.component.html'
  //styleUrls: ['./photo.component.css']
})
export class PhotoComponent implements OnInit {
  photos: Photo[] = []
  photo: Photo = {
    idPhoto: 0,
    nombre: '',
    descripcion: '',
    url: ''
  }

  editado = false;

  constructor(private service: PhotoService){}

  ngOnInit(): void {
      this.obtenerFotos();
  }

  //Metodos CRUD
  obtenerFotos(){
    this.service.getPhotos().subscribe(data => {
      this.photos = data;
    })
  }
  createFoto(){
    this.service.createPhoto(this.photo).subscribe(() => {
      this.limpiar();
      this.obtenerFotos();
    })
  }

  updateFoto(){
    this.service.updatePhoto(this.photo).subscribe(() => {
      this.editado = false;
      this.limpiar();
      this.obtenerFotos();
    })
  }

  deleteFoto(id: number){
    this.service.deletePhoto(id).subscribe(() => {
      this.obtenerFotos();
    })
  }

  limpiar(){
    this.photo = {
      idPhoto: 0,
      nombre: '',
      descripcion: '',
      url: ''
    };
  }

  guardar(){
    if(!this.editado)
    {
      this.createFoto();
    }  
    else{
      this.updateFoto();
    }
  }

  editar(photo: Photo){
    this.photo = {...photo};
    this.editado = true;
  }

  eliminar(id: number){
    if(!confirm("Eliminar registro")){
      return;
    }
    this.deleteFoto(id);
  }
}
