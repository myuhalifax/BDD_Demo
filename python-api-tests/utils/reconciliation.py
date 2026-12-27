"""Data reconciliation helpers, built on Python sets.

This is the same thinking as SQL reconciliation:
- source minus target  -> records missing in the target
  (SQL: LEFT JOIN ... WHERE target.id IS NULL)
- target minus source  -> extra records in the target
- length vs set length -> duplicates
  (SQL: GROUP BY id HAVING COUNT(*) > 1)
"""


def find_missing(source_ids, target_ids):
    """Ids that exist in the source but never landed in the target."""
    return sorted(set(source_ids) - set(target_ids))


def find_extra(source_ids, target_ids):
    """Ids in the target that the source never sent."""
    return sorted(set(target_ids) - set(source_ids))


def find_duplicates(ids):
    """Ids that appear more than once.

    A set removes duplicates, so if the list is longer than the
    set, something is duplicated. This loop names which ones.
    """
    seen = set()
    duplicates = set()
    for record_id in ids:
        if record_id in seen:
            duplicates.add(record_id)
        seen.add(record_id)
    return sorted(duplicates)


def reconcile(source_ids, target_ids):
    """Full reconciliation report for one source/target pair."""
    return {
        "source_count": len(source_ids),
        "target_count": len(target_ids),
        "missing_in_target": find_missing(source_ids, target_ids),
        "extra_in_target": find_extra(source_ids, target_ids),
        "duplicates_in_target": find_duplicates(target_ids),
    }
