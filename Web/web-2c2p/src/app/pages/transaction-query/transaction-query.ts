import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { TransactionQueryRequestModel, TransactionQueryResponseModel } from '../../shared/models/transaction-query.model';
import { MatInputModule } from '@angular/material/input';
import { TransactionTable } from "./transaction-table/transaction-table";
import { TransactionQueryService } from '../../shared/services/transaction-query.service';
import { MatDialog, MatDialogConfig, MatDialogModule } from '@angular/material/dialog';
import { AlertDialog } from '../../shared/dialogs/alert-dialog/alert-dialog';

@Component({
  selector: 'app-transaction-query',
  imports: [CommonModule, MatInputModule, MatDatepickerModule, MatFormFieldModule, MatSelectModule, ReactiveFormsModule, FormsModule, TransactionTable, MatDialogModule],
  templateUrl: './transaction-query.html',
  styleUrl: './transaction-query.css',
  providers: [TransactionQueryService]
})
export class TransactionQuery implements OnInit{

    constructor(private txnService: TransactionQueryService, private dialog: MatDialog) {}

    ngOnInit(): void {
        this.currencyCodeList = this.txnService.getCurrencyCodeList();
        this.statusCodeList = this.txnService.getStatusCodeList();
    }

    private dialogConfig: MatDialogConfig = {
        disableClose: true, 
        data: {
            isError: false,
            message: ""
        }}

    isLoading: boolean = false;

    currencyCodeList: string[] = ["USD","THB","JPY"];
    statusCodeList: string[] = ["A","B","C"];

    hasGenerated: boolean = false;

    response: TransactionQueryResponseModel = new TransactionQueryResponseModel();

    requestModel: TransactionQueryRequestModel = new TransactionQueryRequestModel();

    resetForm() {
        this.requestModel = new TransactionQueryRequestModel();
    }

    queryTransactions() {
        this.isLoading = true;
        this.txnService.queryTransactions(this.requestModel).subscribe((res) =>{
            if(res.status === "0") {
                this.response = res.data;
            } else {
                this.dialogConfig.data.message = res.data;
                this.dialogConfig.data.isError = true;
                const dialogRef = this.dialog.open(AlertDialog, this.dialogConfig)
            }
        })
        this.isLoading = false;
    }
}
