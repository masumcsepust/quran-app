import { Injectable, inject, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

@Injectable({
  providedIn: 'root'
})
export class LanguageService {
  private readonly translate = inject(TranslateService);
  
  readonly currentLang = signal<string>('en');
  
  readonly availableLangs = [
    { code: 'en', name: 'English' },
    { code: 'bn', name: 'বাংলা' },
    { code: 'ar', name: 'العربية' }
  ];

  constructor() {
    this.translate.addLangs(['en', 'bn', 'ar']);
    this.translate.setDefaultLang('en');
    
    const savedLang = localStorage.getItem('app-lang');
    const browserLang = this.translate.getBrowserLang();
    
    const initialLang = savedLang || (browserLang && browserLang.match(/en|bn|ar/) ? browserLang : 'en');
    this.setLanguage(initialLang);
  }

  setLanguage(lang: string) {
    this.translate.use(lang);
    this.currentLang.set(lang);
    localStorage.setItem('app-lang', lang);
    
    // RTL Support for Arabic
    if (lang === 'ar') {
      document.documentElement.dir = 'rtl';
      document.documentElement.lang = 'ar';
    } else {
      document.documentElement.dir = 'ltr';
      document.documentElement.lang = lang;
    }
  }
}
