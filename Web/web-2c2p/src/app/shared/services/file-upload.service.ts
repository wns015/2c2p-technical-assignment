import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { FileUploadModel } from "../models/file-upload.model";
import { Observable } from "rxjs";


@Injectable()
export class FileUploadService {
    constructor(
        private http: HttpClient
    ) {}

    private uploadEndpoint = "" //implement api endpoint

    public uploadInvoiceFile(model: FileUploadModel) : Observable<any> {
        return this.http.post(this.uploadEndpoint, model);
    }
}