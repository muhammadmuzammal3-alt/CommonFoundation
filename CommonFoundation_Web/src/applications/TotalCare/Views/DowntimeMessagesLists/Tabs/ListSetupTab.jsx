import React, { useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import { Row, Container, Col, Button } from "reactstrap";
import ChevronRightIcon from "mdi-react/ChevronRightIcon";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  globalSystemConstants,
  downtimeMessagesListsConstants,
} from "../../../Constants";
import {
  allSharedComponents,
  addInvalidationProperty,
  removeValidationProperty,
} from "../../../../../shared";
import { SCREEN_ELEMENT_TYPES } from "../../../../../system";
import { downtimeMessagesListsActions } from "../../../Redux/Actions";
import { CustomStyle } from "../../../../../shared/components/Multi-Select-Custom-Style/CustomStyle";

//You can extract any shared component needed from here.
const { FormInputWrapper, CustomCheckbox } = allSharedComponents;

const { COMPONENT_NAME } = downtimeMessagesListsConstants;

const ListSetupTab = (props) => {
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedOrganization, setSelectedOrganization] = useState([]);

  const handleSubmit = (event, values) => {
    if (selectedOrganization === null || selectedOrganization.length === 0) {
      return;
    }

    let organizationIds = [];
    selectedOrganization.forEach((organization) => {
      organizationIds = [...organizationIds, organization.id];
    });

    const dataToSend = {
      ...values,
      organizationIds: organizationIds,
    };

    //add case
    if (
      props.downtimeMessagesListsId === null &&
      props.downtimeMessageListDuplicateId === null
    ) {
      props.addListSetupItems({ ...dataToSend });
    } // update case
    else if (props.downtimeMessagesListsId) {
      props.updateListSetupItem(props.downtimeMessagesListsId, {
        ...props.model,
        ...dataToSend,
        id: props.downtimeMessagesListsId,
      });
    } else {
      props.dupicateDowntimeMessageList(props.downtimeMessageListDuplicateId, {
        ...props.model,
        ...dataToSend,
      });
    }

    props.setFormState({
      ...props.formState,
      ...values,
      organizations: selectedOrganization,
    });
  };

  useEffect(() => {
    if (
      props.formState.organizations &&
      props.formState.organizations.length > 0
    )
      setSelectedOrganization(props.formState.organizations);
    else setSelectedOrganization([]);
  }, [props.formState]);

  return (
    <Container>
      <Row>
        <Col>
          <AvForm
            className="form"
            id="ListSetupForm"
            onValidSubmit={handleSubmit}
          >
            <div className="tab__height row m-0 tabs_scrollable">
              <FormInputWrapper
                isRequired
                label="downtime_messages_lists_short_description"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_downtime_messages_lists_short_description"
              >
                <AvField
                  required
                  type="text"
                  name="shortDescription"
                  maxLength="100"
                  className="input-height"
                  value={props.formState.shortDescription}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <FormInputWrapper
                label="downtime_messages_lists_organizations"
                isRequired
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_downtime_messages_lists_organizations"
              >
                <Select
                  styles={CustomStyle}
                  isDisabled={props.model.disabled}
                  maxMenuHeight={200}
                  isMulti
                  name="organizations"
                  options={props.allOrganizations}
                  value={selectedOrganization}
                  getOptionLabel={(x) => x.name}
                  getOptionValue={(x) => x.id}
                  className="custom_zIndex"
                  classNamePrefix=""
                  onChange={setSelectedOrganization}
                  onBlur={() =>
                    addInvalidationProperty(
                      selectedOrganization ? selectedOrganization : [],
                      0
                    )
                  }
                  onMenuOpen={() =>
                    removeValidationProperty(
                      selectedOrganization ? selectedOrganization : [],
                      0
                    )
                  }
                />
              </FormInputWrapper>
              <FormInputWrapper
                isRequired
                label="downtime_messages_lists_long_description"
                itemType={SCREEN_ELEMENT_TYPES.FIELD}
                itemName="field_downtime_messages_lists_long_description"
              >
                <AvField
                  required
                  type="textarea"
                  name="longDescription"
                  maxLength="500"
                  value={props.formState.longDescription}
                  disabled={props.model.disabled}
                />
              </FormInputWrapper>
              <div className="display-none col-md-6 col-sm-6 col-12"></div>
              {!props.model.isActive ? (
                <FormInputWrapper
                  label="is_active"
                  itemName="field_isActive"
                  itemType={SCREEN_ELEMENT_TYPES.FIELD}
                >
                  <CustomCheckbox
                    id="isActive"
                    name="isActive"
                    value={props.model.isActive}
                    disabled={props.model.disabled}
                    className="custom-control custom-checkbox z-index"
                  />
                </FormInputWrapper>
              ) : (
                ""
              )}
            </div>
          </AvForm>
          <hr />
          {spinner(globalSystemConstants.WIZARD_STEP_CHANGE) > -1 ? (
            <div className="text-center mr-3 pull-right">
              <div className="spinner spinner__svg">
                <LoadingIcon />
              </div>
            </div>
          ) : (
            <Button
              type="submit"
              color="success"
              form="ListSetupForm"
              className={`icon icon--right btn btn-next btn-success btn-sm ${
                props.rtl === "rtl" ? "pull-left" : "pull-right"
              } `}
              onClick={() => addInvalidationProperty(selectedOrganization, 0)}
              disabled={props.model.disabled}
            >
              <p>
                {t("next")} <ChevronRightIcon />
              </p>
            </Button>
          )}
        </Col>
      </Row>
    </Container>
  );
};
// Mapping the component's props to the reducer's state
const mapStateToProps = (state) => ({
  rtl: state.rtl.direction,
  spinnerActions: state.system.spinnerActions,
  formState: state.downtimeMessagesLists.formState,
  allOrganizations: state.downtimeMessagesLists.allOrganizations,
  downtimeMessagesListsId: state.downtimeMessagesLists.downtimeMessagesListsId,
  downtimeMessageListDuplicateId:
    state.downtimeMessagesLists.downtimeMessageListDuplicateId,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addListSetupItems: (data) =>
    dispatch(downtimeMessagesListsActions.addListSetupItems(data)),
  updateListSetupItem: (id, data) =>
    dispatch(downtimeMessagesListsActions.updateListSetupItem(id, data)),
  dupicateDowntimeMessageList: (id, data) =>
    dispatch(
      downtimeMessagesListsActions.dupicateDowntimeMessageList(id, data)
    ),
  setFormState: (data) =>
    dispatch(downtimeMessagesListsActions.setFormState(data)),
});

// mapping actions via props
export default connect(mapStateToProps, mapDispatchToProps)(ListSetupTab);
