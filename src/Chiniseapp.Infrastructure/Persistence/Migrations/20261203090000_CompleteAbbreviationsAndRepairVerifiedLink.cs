using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Chiniseapp.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ChiniseDbContext))]
[Migration("20261203090000_CompleteAbbreviationsAndRepairVerifiedLink")]
public class CompleteAbbreviationsAndRepairVerifiedLink : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            INSERT INTO controlled_vocabularies (category,code,display_zh,display_ka,sort_order,is_active)
            SELECT 'abbr'::vocabulary_category,code,code,code,ordinality::int,true
            FROM unnest(ARRAY['და ა.შ.','და მისთ.','გადატ.','ჩვეულ.','ითქმ.','იხ. ანტ.','იხ. სურ.','მაგ.',
                'წ.','წწ.','ახ. წ.','ძვ. წ.','ინგ.','ფრან.','ესპ.','რუს.','გერმ.','იტალ.','სანსკრ.',
                'ბერძ.','ლათ.','არაბ.','ებრ.','იაპ.','მონღ.','მანჯურ.','ტიბეტ.','კორ.']) WITH ORDINALITY AS wanted(code,ordinality)
            ON CONFLICT (category,code) DO UPDATE SET display_zh=EXCLUDED.code,
                sort_order=EXCLUDED.sort_order,is_active=true;
            UPDATE controlled_vocabularies SET is_active=false WHERE category='abbr' AND code='ა.შ.';

            -- Repair only the verified imported mismatch; preserve all text and offsets.
            UPDATE segments s
            SET attributes=jsonb_set(s.attributes,'{targetEntryId}',to_jsonb(destination.id))
            FROM entries source, entries destination, entries wrong
            WHERE s.entry_id=source.id AND source.lemma='控' AND destination.lemma='贵'
                AND (SELECT count(*) FROM entries WHERE lemma='贵')=1
                AND s.segment_type='xr' AND s.attributes->>'target'='贵'
                AND s.attributes->>'targetEntryLemma'='贵'
                AND s.attributes->>'targetEntryId'=wrong.id::text AND wrong.lemma='标测';
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Keep editorial vocabulary and corrected references on rollback; never restore a known bad link.
    }
}
