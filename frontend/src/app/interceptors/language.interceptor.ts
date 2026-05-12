import { HttpInterceptorFn } from '@angular/common/http';

export const languageInterceptor: HttpInterceptorFn = (req, next) => {
  const currentLang = localStorage.getItem('app-lang') || 'en';

  req = req.clone({
    setHeaders: { 'Accept-Language': currentLang }
  });

  return next(req);
};
