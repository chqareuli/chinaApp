// Compatibility entry point. Runtime JSON is now the authoritative UI source.
import fs from 'node:fs';
import { execFileSync } from 'node:child_process';

const georgianOnly = process.argv.includes('--georgian-admin');
const destination = georgianOnly ? 'docs/admin-georgian-to-chinese.json' : 'docs/ui-text-catalog.json';
execFileSync(process.execPath, ['tools/ui-catalog.mjs', 'export', 'admin', destination], { stdio: 'inherit' });
if (georgianOnly) {
  const review = JSON.parse(fs.readFileSync(destination, 'utf8'));
  review.items = review.items.filter(item => /[\u10a0-\u10ff]/u.test(item.currentText));
  review.total = review.items.length;
  fs.writeFileSync(destination, JSON.stringify(review, null, 2) + '\n');
  console.log('Georgian admin review: ' + review.total + ' texts');
}
