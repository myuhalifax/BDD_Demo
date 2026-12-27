"""Reconciliation tests: prove source and target data match."""

from data.test_data import SOURCE_IDS, TARGET_IDS
from utils.reconciliation import (
    find_duplicates,
    find_extra,
    find_missing,
    reconcile,
)


def test_missing_records_are_found():
    # 104 was sent by the source but never landed in the target.
    assert find_missing(SOURCE_IDS, TARGET_IDS) == [104]


def test_extra_records_are_found():
    # 999 is in the target but the source never sent it.
    assert find_extra(SOURCE_IDS, TARGET_IDS) == [999]


def test_duplicates_are_found():
    # 102 landed twice. A set removes the duplicate, so the
    # list is longer than the set: that gap is the signal.
    assert len(TARGET_IDS) > len(set(TARGET_IDS))
    assert find_duplicates(TARGET_IDS) == [102]


def test_clean_data_reconciles_with_no_differences():
    report = reconcile([1, 2, 3], [3, 2, 1])

    assert report["missing_in_target"] == []
    assert report["extra_in_target"] == []
    assert report["duplicates_in_target"] == []
    assert report["source_count"] == report["target_count"] == 3


def test_full_report_matches_expectation():
    report = reconcile(SOURCE_IDS, TARGET_IDS)

    assert report == {
        "source_count": 5,
        "target_count": 6,
        "missing_in_target": [104],
        "extra_in_target": [999],
        "duplicates_in_target": [102],
    }
