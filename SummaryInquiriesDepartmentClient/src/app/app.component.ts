import { Component } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { MasterService } from '../services/master.service';


@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  constructor(
    private router: Router,
    public masterService: MasterService
  ) { }

  title = 'SummaryInquiriesDepartmentClient';

  ngOnInit() {
  }

  goTo(page: 'inquiry' | 'reports') {
    if (page === 'inquiry') {
      this.masterService.currentStep = 1;
      this.router.navigate(['/inquiries-form']);
    } else {
      this.masterService.currentStep = 2;
      this.router.navigate(['/reports']);
    }
  }
}
