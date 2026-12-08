import { uiText } from '../i18n/ui-text';
export type EditorRole =
  'SuperAdmin' | 'ChiefEditor' | 'DeputyChiefEditor' | 'Editor' | 'KaEditor' | 'AssistantEditor';

export interface EditorSummary {
  id: number;
  email: string;
  displayName: string;
  role: EditorRole;
}

export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  editor: EditorSummary;
}

export interface AuthSession extends AuthResponse {}

export const editorRoleLabels: Record<EditorRole, string> = {
  get SuperAdmin() { return uiText('text_23ade95ef81e'); },
  get ChiefEditor() { return uiText('text_6ace52efed0c'); },
  get DeputyChiefEditor() { return uiText('text_bf39d57a3f37'); },
  get Editor() { return uiText('text_a2e98f3e8b73'); },
  get KaEditor() { return uiText('text_28f349acb511'); },
  get AssistantEditor() { return uiText('text_9e9152987902'); },
};

export const editorRoleCodes: Record<EditorRole, string> = {
  SuperAdmin: 'SV',
  ChiefEditor: 'EC',
  DeputyChiefEditor: 'DE',
  Editor: 'CE',
  KaEditor: 'GE',
  AssistantEditor: 'AE',
};
