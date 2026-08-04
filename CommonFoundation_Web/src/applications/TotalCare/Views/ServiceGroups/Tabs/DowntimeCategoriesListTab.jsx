import React from "react";
import Select from "react-select";
import { Label } from "reactstrap";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import Protect from "../../../../../shared/components/RBAC-HOC/Wrapper";

const DowntimeCategoriesListTab = (props) => {
  const { t } = useTranslation("common");

  return (
    <div>
      <div className="roles-tab pt-3 ">
        <div className="h-20rem">
          <div className="row ">
            <div className="col-12 multi-select-height px-1">
              <Label>{t("downtime_categories_list")}</Label>
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_downtime_categories_list"
              >
                <Select
                  name="downtimeCategoryId"
                  options={props.allCatalogueConfiguration}
                  value={props.selectedDowntimeCategory}
                  onChange={props.setSelectedDowntimeCategory}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.name}
                  getOptionValue={(x) => x.id}
                  className="react-select"
                  placeholder={t("select")}
                  classNamePrefix="react-select"
                  isDisabled={props.model.disabled}
                />
              </Protect>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    allCatalogueConfiguration:
      state.catalogueConfiguration.allCatalogueConfiguration,
  };
};

// mapping actions via props
export default connect(mapStateToProps)(DowntimeCategoriesListTab);
