import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { map, Observable, ReplaySubject } from "rxjs";
import { TransactionQueryRequestModel } from "../models/transaction-query.model";


@Injectable()
export class TransactionQueryService {
    constructor(private http: HttpClient) {}

    configEndpoint: string = "http://localhost:8080/api/transaction-query/load-configs"
    queryEndpoint: string = "http://localhost:8080/api/transaction-query/query"

    loadConfigs(): Observable<any> {
        return this.http.get(this.configEndpoint);
    }

    queryTransactions(model: TransactionQueryRequestModel): Observable<any> {
        return this.http.post(this.queryEndpoint, model);
    }
}