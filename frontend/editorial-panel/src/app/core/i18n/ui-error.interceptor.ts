import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { serverUiText } from './ui-text';

function translatedError(body: unknown): unknown {
  if (typeof body === 'string') return serverUiText(body);
  if (!body || typeof body !== 'object' || Array.isArray(body)) return body;
  const result = { ...body } as Record<string, unknown>;
  for (const key of ['title', 'detail', 'message']) {
    if (typeof result[key] === 'string') result[key] = serverUiText(result[key]);
  }
  if (Array.isArray(result['issues'])) result['issues'] = result['issues'].map(issue =>
    issue && typeof issue === 'object' ? {...issue, message: serverUiText(issue.message)} : issue);
  if (result['errors'] && typeof result['errors'] === 'object') {
    result['errors'] = Object.fromEntries(
      Object.entries(result['errors']).map(([key, values]) => [
        key,
        Array.isArray(values)
          ? values.map((value) => (typeof value === 'string' ? serverUiText(value) : value))
          : values,
      ]),
    );
  }
  return result;
}

export const uiErrorInterceptor: HttpInterceptorFn = (request, next) =>
  next(request).pipe(
    catchError((error: unknown) =>
      throwError(() =>
        error instanceof HttpErrorResponse
          ? new HttpErrorResponse({
              error: translatedError(error.error),
              headers: error.headers,
              status: error.status,
              statusText: error.statusText,
              url: error.url ?? undefined,
            })
          : error,
      ),
    ),
  );
