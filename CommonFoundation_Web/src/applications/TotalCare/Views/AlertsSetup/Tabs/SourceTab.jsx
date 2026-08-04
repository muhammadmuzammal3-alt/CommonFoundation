import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { toast } from "react-toastify";
import { useTranslation } from "react-i18next";
import ChevronLeftIcon from "mdi-react/ChevronLeftIcon";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm } from "availity-reactstrap-validation";
import { Container, Row, Col, Button } from "reactstrap";
import { alertsSetupActions } from "../../../Redux/Actions";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { customToast, allSharedComponents } from "../../../../../shared";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper } = allSharedComponents;

const SourceTab = (props) => {
  const { t } = useTranslation("common");

  const [selectedServiceGroups, setSelectedServiceGroups] = useState([]);
  const [selectedServicePoints, setSelectedServicePoints] = useState([]);

  const handleSubmit = () => {
    if (
      (selectedServiceGroups === null ||
        (selectedServiceGroups && selectedServiceGroups.length === 0)) &&
      (selectedServicePoints === null ||
        (selectedServicePoints && selectedServicePoints.length === 0))
    ) {
      customToast(t("please_select_atleast_one_field"), toast.TYPE.ERROR);
      return;
    }

    let dataToSend = {
      servicePoints: selectedServicePoints,
      servicePointGroups: selectedServiceGroups,
    };
    props.setFormState({ ...props.formState, ...dataToSend });
    props.nextStep();
  };

  useEffect(() => {
    setSelectedServicePoints(props.formState.servicePoints);
    setSelectedServiceGroups(props.formState.servicePointGroups);
  }, [props.model, props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm id="sourceForm" className="form" onValidSubmit={handleSubmit}>
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper
                label="service_groups"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_service_groups"
              >
                <Select
                  isMulti
                  styles={CustomStyle}
                  name="serviceGroupsId"
                  options={props.allServiceGroups}
                  value={selectedServiceGroups}
                  onChange={(e) => {
                    setSelectedServiceGroups(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => t(x.name)}
                  getOptionValue={(x) => x.id}
                  className="z-index1"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="service_points"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_service_points"
              >
                <Select
                  isMulti
                  styles={CustomStyle}
                  name="servicePointsId"
                  options={props.allServicePoints}
                  value={selectedServicePoints}
                  onChange={(e) => {
                    setSelectedServicePoints(e);
                  }}
                  maxMenuHeight={200}
                  getOptionLabel={(x) => t(x.name)}
                  getOptionValue={(x) => x.id}
                  className="z-index2"
                  classNamePrefix=""
                  isDisabled={props.model.disabled}
                />
              </FormInputWrapper>
            </div>
          </AvForm>
          <hr />
          <div className="tabs_spinner">
            <Button
              type="button"
              color="success"
              className="icon btn btn-prev btn-success btn-sm pull-left"
              onClick={props.previousStep}
              disabled={props.model.disabled}
            >
              <p>
                <ChevronLeftIcon /> {t("previous")}
              </p>
            </Button>
            <Button
              type="submit"
              color="success"
              form="sourceForm"
              className="icon icon--right btn btn-next btn-success btn-sm pull-right"
              disabled={props.model.disabled}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          </div>
        </Col>
      </Row>
    </Container>
  );
};

// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => {
  return {
    formState: state.alertsSetup.formState,
    allServiceGroups: state.serviceGroups.allServiceGroups,
    allServicePoints: state.totalCareServicePoints.allServicePoints,
  };
};

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => {
  return {
    setFormState: (data) => dispatch(alertsSetupActions.setFormState(data)),
  };
};

//mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(SourceTab);
