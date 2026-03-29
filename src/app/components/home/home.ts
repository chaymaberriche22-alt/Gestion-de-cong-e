import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class HomeComponent {
  features = [
    {
      icon: 'fas fa-calendar-check',
      title: 'Gestion des Congés',
      description: 'Demandez et gérez vos congés facilement'
    },
    {
      icon: 'fas fa-chart-line',
      title: 'Suivi en Temps Réel',
      description: 'Consultez l\'état de vos demandes en temps réel'
    },
    {
      icon: 'fas fa-users',
      title: 'Gestion des Employés',
      description: 'Administrez les employés et leurs congés'
    },
    {
      icon: 'fas fa-bell',
      title: 'Notifications',
      description: 'Recevez des notifications pour vos demandes'
    }
  ];
}


