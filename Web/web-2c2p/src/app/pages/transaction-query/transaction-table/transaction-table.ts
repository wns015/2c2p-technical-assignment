import { Component, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { TransactionModel } from '../../../shared/models/transaction-query.model';
import { MatSort, MatSortModule } from '@angular/material/sort';

@Component({
  selector: 'app-transaction-table',
  imports: [MatTableModule, MatPaginatorModule, MatSortModule],
  templateUrl: './transaction-table.html',
  styleUrl: './transaction-table.css',
})
export class TransactionTable implements OnChanges{

    @Input() transactionData: TransactionModel[];
    @Input() hasGenerated: boolean = false;

    dataSource: MatTableDataSource<TransactionModel>;

    ngOnChanges(changes: SimpleChanges): void {
        if(changes['hasGenerated'] || changes['transactionData']) {
            if(this.hasGenerated) {
                this.dataSource = new MatTableDataSource<TransactionModel>(this.transactionData);
                this.dataSource.paginator = this.paginator;
                this.dataSource.sort = this.sort;
                this.dataSource.sortingDataAccessor = (data, attribute) => data[attribute];
            }
        }

        if(this.transactionData && this.transactionData.length > 0) {
            this.noData = false;
        } else {
            this.noData = true;
        }
    }

    noData: boolean = true;

    @ViewChild(MatSort, {static: true}) sort: MatSort;
    @ViewChild(MatPaginator, {static: true}) paginator: MatPaginator;

    public displayColumns = [
        'transactionId',
        'transactionAmount',
        'transactionStatus'
    ]
}
