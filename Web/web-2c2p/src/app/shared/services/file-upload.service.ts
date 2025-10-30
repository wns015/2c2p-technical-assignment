import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";


@Injectable()
export class FileUploadService {
    constructor(
        private http: HttpClient
    ) {}

    private uploadEndpoint = "" //implement api endpoint

    public uploadInvoiceFile(file: File) : Observable<any> {
        const formData = new FormData();

        formData.append('file', file, file.name)
        return this.http.post(this.uploadEndpoint, formData);
    }
}