import { ChangeDetectorRef, Component, getDebugNode, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { Inquiry } from '../../classes/inquiry';
import { ReportsService } from '../../services/reports.service';
import { HttpClientModule } from '@angular/common/http';
import { get } from 'http';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MasterService } from '../../services/master.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    HttpClientModule,
    MatSnackBarModule
  ],
  providers: [],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.css'
})
export class ReportsComponent {
  constructor(
    public snackBar: MatSnackBar,
    private reportsService: ReportsService,
    public cdr: ChangeDetectorRef,
    private masterService: MasterService
  ) { }

  reports: any[] = [];

  ngOnInit() {
    this.masterService.currentStep = 2;
    this.getDepartmentReport();
  }

  getDepartmentReport() {
    const now = new Date();
    const currentMonth = now.getMonth() + 1;
    const currentYear = now.getFullYear();

    this.reportsService.getReport(currentMonth, currentYear).subscribe(
      data => {
        this.reports = data;
        this.cdr.detectChanges();
      },
      err => {
        console.log(err);
        this.snackBar.open('שגיאה בהוספת הפנייה', 'סגור', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    );
  }
}