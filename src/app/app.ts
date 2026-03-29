import { Component, OnInit, OnDestroy } from '@angular/core';
import { RouterOutlet, Router, NavigationEnd } from '@angular/router';
import { NavigationComponent } from './components/navigation/navigation';
import { AuthService } from './services/auth.service';
import { CommonModule } from '@angular/common';
import { User } from './models';
import { Subscription, filter } from 'rxjs';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, NavigationComponent, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class AppComponent implements OnInit, OnDestroy {
  title = 'leave-management-system';
  currentUser: User | null = null;
  showNavigation = false;
  private userSubscription?: Subscription;
  private routerSubscription?: Subscription;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    // S'abonner aux changements d'utilisateur
    this.userSubscription = this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      this.updateNavigationVisibility();
    });

    // S'abonner aux changements de route
    this.routerSubscription = this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => {
        this.updateNavigationVisibility();
      });

    this.updateNavigationVisibility();
  }

  ngOnDestroy(): void {
    this.userSubscription?.unsubscribe();
    this.routerSubscription?.unsubscribe();
  }

  private updateNavigationVisibility(): void {
    const currentUrl = this.router.url;
    // Ne pas afficher la navigation sur les pages home et login
    this.showNavigation = this.authService.isAuthenticated() && 
                         currentUrl !== '/home' && 
                         currentUrl !== '/login';
  }
}
