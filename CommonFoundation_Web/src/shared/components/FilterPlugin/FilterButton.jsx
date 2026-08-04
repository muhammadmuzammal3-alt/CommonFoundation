import React from "react";
import { Button, ButtonGroup } from "reactstrap";
import { useTranslation } from "react-i18next";

const FilterButton = (props) => {
  const { t } = useTranslation("common");

  const {
    rtl,
    filter,
    setFilterData,
    clearSelection,
    setFilterBanner,
    removeValidation,
    setSelectedNodes,
    setFilterInputList,
    setSelectedServiceGroups,
    selectableDropdownValidation,
  } = props;

  return (
    <>
      {rtl === "rtl" ? (
        <ButtonGroup className="pull-left" dir="ltr">
          <Button
            type="button"
            color="success"
            onClick={() => {
              clearSelection();
              setFilterInputList();
              setSelectedNodes();
              setSelectedServiceGroups();
              setFilterData();
              filter();
              setFilterBanner();
              removeValidation();
            }}
          >
            <i className="fa fa-window-close" /> {t("cancel")}
          </Button>
          <Button
            type="submit"
            color="success"
            onClick={() => selectableDropdownValidation()}
          >
            <i className="fa  fa-filter" />
            {t("apply_filter")}
          </Button>
        </ButtonGroup>
      ) : (
        <ButtonGroup className="pull-right">
          <Button
            type="submit"
            color="success"
            onClick={() => selectableDropdownValidation()}
          >
            <i className="fa  fa-filter" />
            {t("apply_filter")}
          </Button>
          <Button
            type="button"
            color="success"
            onClick={() => {
              clearSelection();
              setFilterInputList();
              setSelectedNodes();
              setSelectedServiceGroups();
              setFilterData();
              filter();
              setFilterBanner();
              removeValidation();
            }}
          >
            <i className="fa fa-window-close" /> {t("cancel")}
          </Button>
        </ButtonGroup>
      )}
    </>
  );
};
export default FilterButton;
