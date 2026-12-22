import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { EditorDirectory, EditorIdentity } from './editor-identity';
import { signal } from '@angular/core';

describe('EditorIdentity work links', () => {
  beforeEach(()=>TestBed.configureTestingModule({providers:[provideRouter([]),{provide:EditorDirectory,useValue:{editors:signal([]),load:()=>{}}}]}));
  it('opens the existing colleague work summary with an explicit stable editor ID', () => {
    const fixture=TestBed.createComponent(EditorIdentity);
    fixture.componentRef.setInput('id',7);fixture.componentRef.setInput('name','Editor name');fixture.componentRef.setInput('workLink',true);
    fixture.detectChanges();
    const link=fixture.nativeElement.querySelector('a');
    expect(link.getAttribute('href')).toBe('/adminpanel/users?workEditorId=7');
    expect(link.textContent.trim()).toBe('Editor name');
  });
  it('keeps unknown identities plain and leaves existing selection buttons functional', () => {
    const fixture=TestBed.createComponent(EditorIdentity);
    fixture.componentRef.setInput('name','Unknown');fixture.componentRef.setInput('workLink',true);fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('a')).toBeNull();
    fixture.componentRef.setInput('workLink',false);fixture.componentRef.setInput('clickable',true);fixture.detectChanges();
    const activated=vi.fn();fixture.componentInstance.activate.subscribe(activated);
    fixture.nativeElement.querySelector('button').click();expect(activated).toHaveBeenCalledOnce();
  });
});
