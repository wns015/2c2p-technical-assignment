export class TransactionQueryRequestModel {
    fromDate: Date = null;
    toDate: Date = null;
    currency: string = null;
    status: string = null;
}

export class TransactionModel {
    transactionDate: Date;
    transactionAmount: string;
    transactionStatus: string;
}

export class TransactionQueryResponseModel {
    transactionData: TransactionModel[] = []
}