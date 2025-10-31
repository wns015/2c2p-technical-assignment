import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FileUploadService } from '../../shared/services/file-upload.service';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { AlertDialog } from '../../shared/dialogs/alert-dialog/alert-dialog';

@Component({
    selector: 'app-file-upload',
    imports: [CommonModule],
    templateUrl: './file-upload.html',
    styleUrl: './file-upload.css',
    providers: [FileUploadService]
})
export class FileUpload {

    constructor(
        private fileUploadService: FileUploadService, private dialog: MatDialog
    ) {}

    isLoading: boolean = false;
    
    allowedExtensions: string[] = ['.csv', '.xml'];
    maxSizeMb: number = 1;
    
    fileSelected: File;
    
    selectedFileName: string | null = null;
    errorMessage: string | null = null;

    private dialogConfig: MatDialogConfig = {
        disableClose: true, 
        data: {
            isError: false,
            message: ""
        }}
    
    onFileSelected(event: Event): void {
        const element = event.target as HTMLInputElement;
        const fileList: FileList | null = element.files;
        
        this.selectedFileName = null;
        this.errorMessage = null;
        
        if (!fileList || fileList.length === 0) {
            return;
        }
        
        const file: File = fileList[0];
        
        const extension = file.name.substring(file.name.lastIndexOf('.')).toLowerCase();
        if (!this.allowedExtensions.includes(extension)) {
            this.errorMessage = `Invalid file type.  Allowed types are: ${this.allowedExtensions}`;
            element.value = '';
            return;
        }
        
        const maxSizeInBytes = this.maxSizeMb * 1024 * 1024;
        if (file.size > maxSizeInBytes) {
            this.errorMessage = `File is too large. Maximum size is ${this.maxSizeMb}MB.`;
            element.value = '';
            return;
        }

        this.selectedFileName = file.name;

        this.fileSelected = file;
    }

    async uploadFile() {
        this.isLoading = true;

        this.fileUploadService.uploadInvoiceFile(this.fileSelected).subscribe((res) => {
            this.dialogConfig.data.message = res.data
            this.dialogConfig.data.isError = res.status === "0" ? false : true;
            const dialogRef = this.dialog.open(AlertDialog, this.dialogConfig);
            this.isLoading = false;
        }, (error) => {
            this.dialogConfig.data.isError = true;
            console.log(error)
            this.dialogConfig.data.message = error.message;
            const dialogRef = this.dialog.open(AlertDialog, this.dialogConfig);
            this.isLoading = false;
        })
    }
}
