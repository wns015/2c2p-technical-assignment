import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FileUploadModel } from '../../shared/models/file-upload.model';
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

    uploadModel: FileUploadModel;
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

        this.uploadModel.file = file;
        this.uploadModel.fileName = this.selectedFileName;
        this.uploadModel.extension = extension;
    }

    async uploadFile() {
        this.isLoading = true;

        this.fileUploadService.uploadInvoiceFile(this.uploadModel).subscribe((res) => {
            if (res.data) {
                //do something
            }
            else {
                //do something
            }
        }, (error) => {
            this.dialogConfig.data.isError = true;
            this.dialogConfig.data.message = "Something went wrong" //fix after testing response
            const dialogRef = this.dialog.open(AlertDialog, this.dialogConfig);
            this.isLoading = false;
        })
    }
}
