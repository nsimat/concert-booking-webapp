import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from './core/components/header/header';
import { SideBar } from './core/components/side-bar/side-bar';
import { Footer } from './core/components/footer/footer';

@Component({
  imports: [RouterOutlet, Header, SideBar, Footer],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('concert-booking-ui');
}
