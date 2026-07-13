import { Injectable } from "@angular/core";

@Injectable({
  providedIn: 'root'
})
export class ThemeService {
  private darkClassPalette = 'ion-palette-dark';
  private darkClass = 'dark-mode';

  constructor() {
    const saved = localStorage.getItem('dark-mode');
    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
    const isDark = saved ? saved === 'true' : prefersDark;
    this.setDarkMode(isDark);

  }

  toggleDarkMode() {
    const isDark = document.documentElement.classList.contains(this.darkClass);
    this.setDarkMode(!isDark);
  }

  setDarkMode(shouldEnable: boolean) {
    document.documentElement.classList.toggle(this.darkClassPalette, shouldEnable);
    document.body.classList.toggle(this.darkClass, shouldEnable);

    const ionApp = document.querySelector('ion-app');
    ionApp?.classList.toggle(this.darkClass, shouldEnable);

    localStorage.setItem('dark-mode', String(shouldEnable));
  }

  // setDarkMode(shouldEnable: boolean) {
  //   document.body.classList.toggle(this.darkClass, shouldEnable);

  //   const ionApp = document.querySelector('ion-app');
  //   ionApp?.classList.toggle(this.darkClass, shouldEnable);

  //   localStorage.setItem('dark-mode', String(shouldEnable));
  // }


  isDarkMode(): boolean {
    return localStorage.getItem('dark-mode') === 'true';
  }


}
