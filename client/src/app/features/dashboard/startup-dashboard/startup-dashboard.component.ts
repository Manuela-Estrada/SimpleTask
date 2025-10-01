import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SidebarComponent } from "../../../shared/components/sidebar/sidebar.component";
import { RouterLink, RouterModule } from '@angular/router';
import { HeaderComponent } from '../../../shared/components/header/header.component';

@Component({
  selector: 'app-startup-dashboard',
  standalone: true,
  imports: [CommonModule, SidebarComponent, RouterModule, HeaderComponent],
  templateUrl: './startup-dashboard.component.html',
  styleUrls: ['./startup-dashboard.component.scss']
})
export class StartupDashboardComponent {

}
