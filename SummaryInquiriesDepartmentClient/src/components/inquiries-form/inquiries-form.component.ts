import { ChangeDetectorRef, Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select'; // הוסף שורה זו
import { Inquiry } from '../../classes/inquiry';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { InquiriesService } from '../../services/inquiries.service';
import { DepartmentsService } from '../../services/departments.service';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MasterService } from '../../services/master.service';

@Component({
  selector: 'app-inquiries-form',
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatInputModule,
    MatFormFieldModule,
    MatSelectModule,
    HttpClientModule,
    MatSnackBarModule
  ],
  templateUrl: './inquiries-form.component.html',
  styleUrl: './inquiries-form.component.css'
})
export class InquiriesFormComponent {
  constructor(
    public inquiriesService: InquiriesService,
    public departmentsService: DepartmentsService,
    public cdr: ChangeDetectorRef,
    private snackBar: MatSnackBar,
    private masterService: MasterService
  ) { }

  inquiry: Inquiry = new Inquiry(0, '', '', '', 0, '', new Date());

  ngOnInit() {
    this.masterService.currentStep = 1;
    this.getDepartments();
  }

  onSubmit(form: any) {
    console.log(this.inquiry);
    this.addInquiry();
  }

  addInquiry() {
    this.inquiriesService.AddInquiry(this.inquiry).subscribe(
      data => {
        this.snackBar.open('הפנייה נוספה בהצלחה!', 'סגור', {
          duration: 3000,
          horizontalPosition: 'center',
          verticalPosition: 'top',
          panelClass: ['success-snackbar']
        });
        this.inquiry = new Inquiry(0, '', '', '', 0, '', new Date());
        this.cdr.detectChanges();

      },
      err => {
        console.log(err);
        this.snackBar.open('שגיאה בהוספת הפנייה', 'סגור', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
        this.cdr.detectChanges();
      }
    );

  }

  getDepartments() {
    this.departmentsService.getDepartments().subscribe(
      data => {
        this.departmentsService.departments = data;
        this.cdr.detectChanges();
      },
      err => {
        console.log(err);
        this.snackBar.open('שגיאה בקבלת רשימת מחלקות', 'סגור', {
          duration: 3000,
          panelClass: ['error-snackbar']
        });
      }
    );
  }


}
