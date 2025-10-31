import { CommonModule } from '@angular/common';
import { Component, HostListener } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { FileUploadService } from '../shared/services/file-upload.service';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { AlertDialog } from '../shared/dialogs/alert-dialog/alert-dialog';

@Component({
    selector: 'app-header',
    imports: [CommonModule],
    templateUrl: './header.html',
    styleUrl: './header.css',
    providers: [FileUploadService]
})
export class Header {
    @HostListener('window:resize', ['$event'])
    getScreenSize(event?){
        this.screenWidth = window.innerWidth;
    }

    isResetting: boolean = false;

    private dialogConfig: MatDialogConfig = {
        disableClose: true, 
        data: {
            isError: false,
            message: ""
        }}
    
    public subRoute: Subscription;
    
    public screenWidth: number;
    
    constructor(private router: Router, private fileService: FileUploadService, private dialog: MatDialog) { }
    
    currentPage: string = "";
    
    ngOnInit(): void {
        this.subRoute = this.router.events.subscribe((event)=>{
            if(event instanceof NavigationEnd){
                this.currentPage = event.url
            }
        })
    }
    
    headerNav(page: string){
        this.router.navigate([page])
    }

    resetData(){
        this.isResetting = true;
        this.fileService.resetData().subscribe((res) =>{
            this.dialogConfig.data.message = res.data
            this.dialogConfig.data.isError = res.status === "0" ? false : true;
        }, (error) => {
            this.dialogConfig.data.isError = true;
            console.log(error)
            this.dialogConfig.data.message = error.message;
        })
        const dialogRef = this.dialog.open(AlertDialog, this.dialogConfig);
        this.isResetting = false;
    }
}
