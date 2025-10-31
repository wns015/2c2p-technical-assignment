import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";


@Injectable()
export class FileUploadService {
    constructor(
        private http: HttpClient
    ) {}

    private uploadEndpoint = "http://localhost:8080/api/upload-invoice/upload"
    private resetDataEndpoint = "http://localhost:8080/api/upload-invoice/reset"

    public uploadInvoiceFile(file: File) : Observable<any> {
        const formData = new FormData();

        formData.append('file', file, file.name)
        return this.http.post(this.uploadEndpoint, formData);
    }

    public resetData() : Observable<any> {
        return this.http.get(this.resetDataEndpoint);
    }
}