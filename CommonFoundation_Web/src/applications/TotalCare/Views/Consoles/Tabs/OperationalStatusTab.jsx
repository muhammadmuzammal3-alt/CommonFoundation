import React from "react";
import { useTranslation } from "react-i18next";
import {
  AvCheckboxGroup,
  AvCheckbox,
  AvForm,
} from "availity-reactstrap-validation";
import { allSharedComponents } from "../../../../../shared";
import {
  SCREEN_ELEMENT_TYPES,
  OPERATIONAL_STATUS,
} from "../../../../../system";

//You can extract any shared component needed from here.
const { FormInputWrapper } = allSharedComponents;

const OperationalStatusTab = (props) => {
  const { t } = useTranslation("common");

  return (
    <div className="roles-tab pt-3 ">
      <AvForm>
        <FormInputWrapper
          isRequired
          label="operational_status"
          itemType={SCREEN_ELEMENT_TYPES.FIELD}
          itemName="field_operational_status"
        >
          <AvCheckboxGroup
            name="operationalStatusIds"
            className="custom_checkbox"
            value={props.selectedOperationalStatus}
          >
            <AvCheckbox
              customInput
              label={t("all_fine")}
              value={OPERATIONAL_STATUS.ALL_FINE}
              disabled={props.model.disabled}
              onClick={(e) => props.operationalStatusHandler(e)}
              className="chkbox__rtl"
            />
            <AvCheckbox
              customInput
              label={t("working_needs_attention")}
              value={OPERATIONAL_STATUS.ATTENTION}
              disabled={props.model.disabled}
              onClick={(e) => props.operationalStatusHandler(e)}
              className="chkbox__rtl"
            />
            <AvCheckbox
              customInput
              label={t("working_with_errors")}
              value={OPERATIONAL_STATUS.ERRORS}
              disabled={props.model.disabled}
              onClick={(e) => props.operationalStatusHandler(e)}
              className="chkbox__rtl"
            />
            <AvCheckbox
              customInput
              label={t("out_of_order")}
              value={OPERATIONAL_STATUS.OUT_OF_ORDER}
              disabled={props.model.disabled}
              onClick={(e) => props.operationalStatusHandler(e)}
              className="chkbox__rtl"
            />
            <AvCheckbox
              customInput
              label={t("unknown")}
              value={OPERATIONAL_STATUS.UNKNOWN}
              disabled={props.model.disabled}
              onClick={(e) => props.operationalStatusHandler(e)}
              className="chkbox__rtl"
            />
          </AvCheckboxGroup>
        </FormInputWrapper>
      </AvForm>
    </div>
  );
};

export default OperationalStatusTab;
