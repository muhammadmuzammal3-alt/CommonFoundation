import React, { forwardRef } from "react";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Button, ButtonGroup } from "reactstrap";
import Protect from "../RBAC-HOC/Wrapper";
import ExportDropdown from "./ExportDropdown";
import ActionsDropdown from "./ActionsDropdown";
import { SCREEN_ELEMENT_TYPES } from "../../../system/global-enums";

const Toolbar = forwardRef((props, ref) => {
  const { t } = useTranslation("common");

  const { screenConfiguration } = props;

  return (
    <React.Fragment>
      <ButtonGroup
        className={props.rtl.direction === "rtl" ? "" : "pull-right"}
        dir="ltr"
      >
        <ExportDropdown {...props} ref={ref} />

        <ActionsDropdown {...props} />

        {screenConfiguration.addNew ? (
          <Protect itemType={SCREEN_ELEMENT_TYPES.BUTTON} itemName="btn_add">
            <Button
              color="success"
              className="px-4"
              onClick={() => {
                if (props.resetModel) {
                  props.resetModel();
                }
                if (props.toggle) {
                  props.toggle(true);
                }
              }}
              disabled={props.isFormActivity}
            >
              <i className="fa  fa-plus" />{" "}
              <span className="names-on-smaller-screens">{t("add_new")}</span>
            </Button>
          </Protect>
        ) : (
          ""
        )}

        {screenConfiguration.filter ? (
          <Protect itemType={SCREEN_ELEMENT_TYPES.BUTTON} itemName="btn_filter">
            <Button
              color="success"
              className="px-4"
              onClick={() => {
                props.toggleCollapse();
              }}
              disabled={props.isFormActivity}
            >
              <i className="fa  fa-filter" />{" "}
              <span className="names-on-smaller-screens">{t("filter")}</span>
            </Button>
          </Protect>
        ) : (
          ""
        )}
      </ButtonGroup>
    </React.Fragment>
  );
});

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps, null, {
  forwardRef: true,
})(Toolbar);
