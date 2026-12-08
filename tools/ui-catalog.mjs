import fs from 'node:fs';
import path from 'node:path';

const directory='frontend/editorial-panel/public/i18n';
const read=name=>JSON.parse(fs.readFileSync(path.join(directory,name+'.json'),'utf8'));
const tokens=value=>[...new Set([...value.matchAll(/\{([^{}]+)\}/g)].map(m=>m[1]))].sort().join('|');
const allowed=['admin','site.ka','site.en','site.zh'];
const [command='check',name='admin',filename]=process.argv.slice(2);
if(!allowed.includes(name))throw new Error('Choose admin, site.ka, site.en or site.zh.');
const catalog=read(name),base=read(name.startsWith('site.')?'site.ka':name);

if(command==='check'){
  const admin=read('admin'),site=read('site.ka'),protectedLabels=read('dictionary-labels');
  for(const language of allowed){
    const values=read(language),reference=language==='admin'?admin:site;
    for(const[key,value]of Object.entries(values)){
      if(typeof value!=='string'||!Object.hasOwn(reference,key))throw new Error(language+': unknown key or invalid value '+key);
      if(value&&tokens(value)!==tokens(reference[key]))throw new Error(language+': invalid placeholders '+key);
      if(!value&&(language==='admin'||language==='site.ka'))throw new Error(language+': missing default '+key);
    }
    if(Object.keys(values).length!==Object.keys(reference).length)throw new Error(language+': incomplete key set');
  }
  const known=new Set([...Object.keys(admin),...Object.keys(site),...Object.keys(protectedLabels)]);
  function scan(dir){for(const e of fs.readdirSync(dir,{withFileTypes:true})){
    const file=path.join(dir,e.name);if(e.isDirectory())scan(file);
    else if(/\.(ts|html)$/.test(file)&&!file.endsWith('.spec.ts')){
      for(const m of fs.readFileSync(file,'utf8').matchAll(/uiText\(['"](text_[a-z0-9]+)['"]/g))
        if(!known.has(m[1]))throw new Error(file+': missing key '+m[1]);
    }
  }}scan('frontend/editorial-panel/src/app');
  console.log(JSON.stringify({admin:Object.keys(admin).length,site:Object.keys(site).length,verified:'all JSON values, placeholders and source references'}));
}else if(command==='export'){
  if(!filename)throw new Error('Provide an output JSON path.');
  const source=JSON.parse(fs.readFileSync('docs/ui-translation-source.json','utf8'));
  const items=Object.keys(catalog).map(id=>({id,currentText:base[id],translation:name==='admin'||name==='site.ka'?'':catalog[id],
    occurrences:source.items.find(item=>item.id===id)?.occurrences??[]}));
  fs.writeFileSync(filename,JSON.stringify({catalog:name,instructions:'Fill only translation with the complete display text. For admin use English · 中文. Preserve IDs and {parameters}.',total:items.length,items},null,2)+'\n');
  console.log(filename+': '+items.length+' texts');
}else if(command==='import'){
  if(!filename)throw new Error('Provide the completed JSON path.');
  const input=JSON.parse(fs.readFileSync(filename,'utf8')),seen=new Set();let count=0;
  // Validate the whole file before writing anything.
  for(const item of input.items){
    if(seen.has(item.id)||!Object.hasOwn(catalog,item.id)||typeof item.translation!=='string')throw new Error('Invalid or duplicate translation ID: '+item.id);
    seen.add(item.id);
    if(item.translation&&tokens(item.translation)!==tokens(base[item.id]))throw new Error('Preserve placeholders for '+item.id);
    if(item.translation.trim()){catalog[item.id]=item.translation;count++;}
  }
  fs.writeFileSync(path.join(directory,name+'.json'),JSON.stringify(catalog,null,2)+'\n');
  console.log('Imported '+count+' translations into '+name+'.json');
}else throw new Error('Use check, export or import.');
