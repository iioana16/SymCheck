import { Component, OnInit } from '@angular/core'; 
import { AuthService } from 'src/app/services/auth/auth.service';
import { HistoryService } from 'src/app/services/history/history.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.css']
})
export class ProfileComponent implements OnInit {
  user: any;
  historyCount: number = 0;

  constructor(
    private authService: AuthService,
    private historyService: HistoryService,
    private router: Router 
  ) {}

  ngOnInit(): void {
    this.authService.getLoggedInUser().subscribe(user => {
      this.user = user;
      if (user) {
        const userId = this.authService.getUserId();
        if (userId) {
          this.historyService.getHistory(userId).subscribe({
            next: (entries) => {
              this.historyCount = entries.length;
            },
            error: () => {
              this.historyCount = 0;
            }
          });
        }
      }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']); 
  }
}