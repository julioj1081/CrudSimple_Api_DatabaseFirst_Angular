import {Injectable} from "@angular/core"
import {HttpClient} from "@angular/common/http"
import {Observable} from "rxjs"
import {Photo} from "../Models/Photo"



@Injectable({
  providedIn:'root'
})
export class PhotoService{
  private api = "https://localhost:7201/api/Foto"
  constructor(private http:HttpClient){}

  getPhotos(): Observable<Photo[]> {
    return this.http.get<Photo[]>(`${this.api}/GetPhotos`);
  }

  getPhoto(id: number): Observable<Photo> {
    return this.http.get<Photo>(`${this.api}/GetPhoto/${id}`);
  }

  createPhoto(photo: Photo): Observable<any> {
    return this.http.post(`${this.api}/CreatePhoto`, photo, {responseType: 'text'});
  }

  updatePhoto(photo: Photo): Observable<any> {
    return this.http.put(`${this.api}/UpdatePhoto`, photo, {responseType: 'text'});
  }

  deletePhoto(id: number): Observable<any> {
    return this.http.delete(`${this.api}/DeletePhoto?id=${id}`, {responseType: 'text'});
  }
}
