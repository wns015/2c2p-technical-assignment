import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { map, Observable } from "rxjs";
import { TransactionQueryRequestModel } from "../models/transaction-query.model";


@Injectable()
export class TransactionQueryService {
    constructor(private http: HttpClient) {}

    configEndpoint: string = "http://localhost:8080/api/transaction-query/load-configs"
    queryEndpoint: string = "http://localhost:8080/api/transaction-query/query"

    private currencyCodeList: string[] = [];
    private statusCodeList: string[] = [];

    getCurrencyCodeList(){
        return this.currencyCodeList;
    }

    getStatusCodeList(){
        return this.statusCodeList;
    }

    loadConfigs() {
        if(this.currencyCodeList.length === 0 || this.statusCodeList.length === 0) {
            this.getConfigs().subscribe((res) => {
                if (res.data) {
                    this.currencyCodeList = res.data.currencyList;
                    this.statusCodeList = res.data.statusList;
                }
            })
        }
    }

    private getConfigs(): Observable<any> {
        return this.http.get(this.configEndpoint);
    }

    queryTransactions(model: TransactionQueryRequestModel): Observable<any> {
        return this.http.post(this.queryEndpoint, model);
    }
}