import { duplicatePosIssues, entrySaveIssues, entryStructureIssues } from './entry-validation';
import { SaveEntryContentRequest, VocabularyItem } from './entry.models';

const vocabulary: VocabularyItem[] = [
  {id:1,category:'pos',code:'名',label:'名',sortOrder:1},
  {id:2,category:'style',code:'成',label:'成',sortOrder:1},
  {id:3,category:'style',code:'喻',label:'喻',sortOrder:2},
];
const base = (): SaveEntryContentRequest => ({lemma:'家常便饭',pinyins:[{id:1,value:'jiāchángbiànfàn',order:0}],complexForms:[],
  homonyms:[],gramGroups:[],directPoses:[],senses:[],rowVersion:1,markers:[],crossReferences:[]});
const sense = (definition='meaning'): any => ({number:1,definition,examples:[],markers:[],crossReferences:[]});
const reference: any = {type:'see',targetEntryId:9,targets:[]};

it('accepts inline XR-only content without classification but validates real surrounding definitions', () => {
  const content = base();
  const display = '(იგივეა, რაც 散光 2)';
  const xr = {...reference,displayText:display,placement:'Inline',textField:'definition',textOffset:0};
  content.senses = [{...sense(display),crossReferences:[xr]}];
  expect(entryStructureIssues(content,vocabulary)).toEqual([]);
  content.senses[0].definition += ' რეალური განმარტება';
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['entry/S1/definition']);
});

it('requires own content for each sibling sense and counts all senses under a homograph', () => {
  const content = base();
  const group: any = {pos:'名',senses:[sense(''),sense('')],markers:[],crossReferences:[reference]};
  content.gramGroups = [group];
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['entry/G1/S1','entry/G1/S2']);
  group.senses[0].crossReferences = [reference];
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['entry/G1/S2']);
  content.gramGroups = [];
  const h:any = {pinyinIds:[1],gramGroups:[{...group,senses:[sense('')],crossReferences:[]}],directSenses:[sense('')],markers:[],crossReferences:[reference]};
  content.homonyms = [h,{...h,gramGroups:[],directSenses:[]}];
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['H1/S1','H1/G1/S1']);
});

it('accepts inherited and own styles without requiring POS',()=>{
  const content=base();content.markers=[{id:null,category:'Style',value:'成'}];
  content.senses=[sense(),{...sense(),markers:[{category:'Style',value:'喻'}]}];
  expect(entryStructureIssues(content,vocabulary)).toEqual([]);
  content.markers=[{id:null,category:'Domain',value:'成'}];
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['entry/S1/definition']);
});

it('allows shared Pinyin and XR-only homographs but checks every example',()=>{
  const content=base();const h:any={pinyinIds:[1],gramGroups:[],directSenses:[],crossReferences:[reference],markers:[]};
  content.homonyms=[h,h];expect(entryStructureIssues(content,vocabulary)).toEqual([]);
  content.homonyms=[{...h,directSenses:[{...sense(''),examples:[{zh:'123',ka:''}]}]},h];
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['H1/S1/E1/zh','H1/S1/E1/ka']);
});

it('accepts group-level references with empty senses and blocks duplicate POS',()=>{
  const content=base();const group:any={pos:'名',senses:[sense('')],markers:[],crossReferences:[reference]};
  content.gramGroups=[group];expect(entryStructureIssues(content,vocabulary)).toEqual([]);
  content.gramGroups=[group,group];
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['entry/G2/pos']);
  expect(entrySaveIssues(content).map(i=>i.path)).toEqual(['entry/G2/pos']);
  content.gramGroups=[{...group,crossReferences:[{...reference,targetEntryId:null}]}];
  expect(entryStructureIssues(content,vocabulary).map(i=>i.path)).toEqual(['entry/G1/S1']);
});

it('allows the same POS under different homographs and checks root direct POS peers',()=>{
  const content=base(); const group:any={pos:'名',senses:[sense()],markers:[],crossReferences:[]};
  const h:any={pinyinIds:[1],gramGroups:[group],directSenses:[],markers:[],crossReferences:[]};
  content.homonyms=[h,h];expect(entryStructureIssues(content,vocabulary)).toEqual([]);
  content.homonyms=[{...h,gramGroups:[group,group]},h];
  expect(duplicatePosIssues(content).map(i=>i.path)).toEqual(['H1/G2/pos']);
  content.homonyms=[];content.gramGroups=[group];content.directPoses=[group];
  expect(duplicatePosIssues(content).map(i=>i.path)).toEqual(['entry/POS1/pos']);
});

it('blocks duplicate and over-limit forms independently of incomplete structure',()=>{
  const content=base();content.pinyins=[{id:1,value:'cè',order:0},{id:2,value:' CÈ ',order:1}];
  content.complexForms=Array.from({length:4},(_,i)=>({id:null,value:String(i),order:i}));
  expect(entrySaveIssues(content).map(i=>i.path)).toEqual(['pinyins','complexForms']);
});
