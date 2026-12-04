// Recognize legacy/plain-text abbreviations without inserting annotation records
// or changing stored text and offsets. Longest alternatives win (e.g. და ა.შ.).
const abbreviations = ['და ა.შ.','და მისთ.','გადატ.','ჩვეულ.','ითქმ.','იხ. ანტ.','იხ. სურ.','მაგ.',
  'წ.','წწ.','ახ. წ.','ძვ. წ.','ინგ.','ფრან.','ესპ.','რუს.','გერმ.','იტალ.','სანსკრ.',
  'ბერძ.','ლათ.','არაბ.','ებრ.','იაპ.','მონღ.','მანჯურ.','ტიბეტ.','კორ.','ა.შ.'];
const pattern = new RegExp('(?<![\\p{L}\\p{N}])(' + abbreviations
  .sort((a,b)=>b.length-a.length).map(value=>value.replace(/[.*+?^${}()|[\]\\]/g,'\\$&')).join('|') + ')(?![\\p{L}\\p{N}])','gu');

export function abbreviationRuns<T extends { text:string; italic?:boolean; target?:number|null; image?:unknown; referenceText?:boolean }>(parts:T[]): T[] {
  return parts.flatMap(part=> {
    if (part.italic || part.target || part.image || part.referenceText) return [part];
    const result:T[]=[];
    let offset=0;
    for (const match of part.text.matchAll(pattern)) {
      if (match.index>offset) result.push({...part,text:part.text.slice(offset,match.index)});
      result.push({...part,text:match[0],italic:true});
      offset=match.index+match[0].length;
    }
    if (offset<part.text.length) result.push({...part,text:part.text.slice(offset)});
    return result;
  });
}
