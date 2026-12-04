using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Chiniseapp.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ChiniseDbContext))]
[Migration("20261204070000_RepairVerifiedImportedPosReferences")]
public class RepairVerifiedImportedPosReferences : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            WITH verified AS (
                SELECT xr.id, xr.entry_id, grp.id AS parent_id
                FROM (VALUES (220,'弥勒',4294,4291,'弥勒佛'),
                             (222,'马铃薯',4304,4302,'土豆儿'),
                             (268,'分米',5346,5343,'公寸')) AS expected(entry_id,lemma,xr_id,group_id,target)
                JOIN entries e ON e.id=expected.entry_id AND e.lemma=expected.lemma
                JOIN segments xr ON xr.id=expected.xr_id AND xr.entry_id=e.id
                JOIN segments grp ON grp.id=expected.group_id AND grp.entry_id=e.id
                WHERE xr.segment_type='xr' AND xr.placement='attached'
                    AND xr.parent_segment_id IS NULL AND xr.attributes->>'type'='seeAlso'
                    AND xr.attributes->>'target'=expected.target AND xr.attributes->>'textField' IS NULL
                    AND grp.segment_type='gram_grp' AND grp.parent_segment_id IS NULL
                    AND (SELECT count(*) FROM segments g WHERE g.entry_id=e.id AND g.segment_type='gram_grp')=1
                    AND EXISTS (SELECT 1 FROM segments pos WHERE pos.parent_segment_id=grp.id
                        AND pos.entry_id=e.id AND pos.segment_type='pos')
            ), moved AS (
                UPDATE segments xr SET parent_segment_id=v.parent_id
                FROM verified v WHERE xr.id=v.id
                RETURNING xr.id,xr.entry_id,xr.parent_segment_id
            ), versioned AS (
                -- Invalidate open editors' xmin without changing authorship or editorial dates.
                UPDATE entries e SET updated_at_utc=e.updated_at_utc
                WHERE e.id IN (SELECT entry_id FROM moved) RETURNING e.id
            )
            INSERT INTO audit_log_entries (entity_type,entity_id,action,performed_by_editor_id,
                performed_at_utc,old_value,new_value,notes)
            SELECT 'LegacyReferenceScopeRepair',m.entry_id,'other',1,now(),
                jsonb_build_object('segmentId',m.id,'parentSegmentId',NULL),
                jsonb_build_object('segmentId',m.id,'parentSegmentId',m.parent_segment_id),
                '20261204070000: verified imported prefix reference moved after POS; automated data repair'
            FROM moved m JOIN entries e ON e.id=m.entry_id;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Preserve corrected editorial data on binary rollback.
    }
}
