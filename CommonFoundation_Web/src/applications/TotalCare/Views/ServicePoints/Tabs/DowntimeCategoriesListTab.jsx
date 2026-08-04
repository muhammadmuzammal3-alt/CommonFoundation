import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { Container, Row, Col, Button, Label } from "reactstrap";
import { servicePointsConstants } from "../../../Constants";
import { SCREEN_ELEMENT_TYPES, GENERIC_CRUD } from "../../../../../system";
import { servicePointsActions } from "../../../Redux/Actions";
import Protect from "../../../../../shared/components/RBAC-HOC/Wrapper";

const { COMPONENT_NAME } = servicePointsConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const DowntimeCategoriesListTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedDowntimeCategory, setSelectedDowntimeCategory] = useState(
    props.model.downtimeMessageCategory
  );

  useEffect(() => {
    if (selectedDowntimeCategory) {
      props.setSelectedDowntimeCategory(selectedDowntimeCategory);
    }
    // eslint-disable-next-line
  }, [selectedDowntimeCategory]);

  return (
    <Container>
      <Row>
        <Col>
          <div className="tab__height">
            <div className="col-12 multi-select-height px-1">
              <Label>{t("downtime_categories_list")}</Label>
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_downtime_categories_list"
              >
                <Select
                  name="downtimeCategoryId"
                  options={props.allDowntimeMessagesList}
                  value={selectedDowntimeCategory}
                  onChange={setSelectedDowntimeCategory}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => x.shortDescription}
                  getOptionValue={(x) => x.id}
                  className="react-select"
                  placeholder={t("select")}
                  classNamePrefix="react-select"
                  isDisabled={props.model.disabled}
                />
              </Protect>
            </div>
          </div>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousTab}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            {props.isMultiEditEnabled ? (
              spinner(CREATE + UPDATE) > -1 ? (
                <div className="text-center mr-3 pull-right">
                  <div className="spinner spinner__svg">
                    <LoadingIcon />
                  </div>
                </div>
              ) : (
                <Button
                  type="button"
                  color="success"
                  className="btn btn-submit btn-success btn-sm pull-right"
                  disabled={props.model.disabled}
                  onClick={() => props.onSubmit()}
                >
                  {props.model.id ? t("update") : t("submit")}
                </Button>
              )
            ) : (
              <Button
                type="button"
                color="success"
                className={`icon icon--right btn btn-next btn-success btn-sm ${
                  props.rtl === "rtl" ? "pull-left" : "pull-right"
                } `}
                disabled={props.model.disabled}
                onClick={props.nextTab}
              >
                <p>
                  {t("next")} <ChevronRightIcon />
                </p>
              </Button>
            )}
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    rtl: state.rtl.direction,
    selectedRows: state.system.selectedRows,
    spinnerActions: state.system.spinnerActions,
    allDowntimeMessagesList:
      state.downtimeMessagesLists.allDowntimeMessagesList,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setSelectedDowntimeCategory: (data) =>
      dispatch(servicePointsActions.setSelectedDowntimeCategory(data)),
  };
};

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(DowntimeCategoriesListTab);
