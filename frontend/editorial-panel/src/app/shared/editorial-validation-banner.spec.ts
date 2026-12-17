import { TestBed } from '@angular/core/testing';
import { EditorialValidationBanner } from './editorial-validation-banner';

it('renders persistent warning reasons with readable example locations and no icon', () => {
  const fixture = TestBed.createComponent(EditorialValidationBanner);
  fixture.componentRef.setInput('title', 'Changes saved. Some fields are incomplete.');
  fixture.componentRef.setInput('issues', [{ path: 'H2/G1/S2/E3/ka', message: 'Enter the Georgian translation for this example.' }]);
  fixture.detectChanges();
  const banner = fixture.nativeElement.querySelector('section');
  expect(banner.getAttribute('role')).toBe('status');
  expect(banner.querySelector('strong').textContent).toContain('Changes saved.');
  expect(banner.textContent).toContain('Example 3');
  expect(banner.textContent).toContain('Georgian translation');
  expect(banner.textContent).not.toContain('H2/G1');
  expect(banner.querySelector('svg, img, .icon')).toBeNull();
  fixture.componentRef.setInput('blocked', true);
  fixture.detectChanges();
  expect(banner.classList.contains('blocked')).toBe(true);
  expect(banner.getAttribute('role')).toBe('alert');
});
